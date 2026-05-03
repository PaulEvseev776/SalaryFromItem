<?xml version="1.0"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">

    <xsl:output method="xml" indent="yes"/>

    <xsl:template match="Pay">
        <Employees>
            <xsl:apply-templates/>
        </Employees>
    </xsl:template>

    <xsl:template match="item">
    	<xsl:choose>
    		<xsl:when test="name(..)=&quot;Pay&quot;">
				<xsl:variable name="name" select="@name" />
				<xsl:variable name="surname" select="@surname" />
				
				<xsl:choose>
					<xsl:when test="preceding-sibling::item[@name=$name]
									and preceding-sibling::item[@surname=$surname]" />
					<xsl:otherwise> 
						<Employee>
							<xsl:attribute name="name">
								<xsl:value-of select="@name"/>
							</xsl:attribute>

							<xsl:attribute name="surname">
								<xsl:value-of select="@surname"/>
							</xsl:attribute>
           
							<xsl:call-template name="follow">
								<xsl:with-param name="start" select="." />
							</xsl:call-template>
						</Employee>
					</xsl:otherwise>
				</xsl:choose> 
			</xsl:when>
			
			<xsl:otherwise>
				<xsl:variable name="name" select="@name" />
				<xsl:variable name="surname" select="@surname" />
		
				<xsl:choose>
					<xsl:when test="(../preceding-sibling::*[item/@name=$name
								and item/@surname=$surname] )
						or (preceding-sibling::*[@name=$name and @surname=$surname])" />
					<xsl:otherwise>
						<Employee>
							<xsl:attribute name="name">
								<xsl:value-of select="@name"/>
							</xsl:attribute>

							<xsl:attribute name="surname">
								<xsl:value-of select="@surname"/>
							</xsl:attribute>
           
							<xsl:call-template name="followparent">
								<xsl:with-param name="start" select="." />
								<xsl:with-param name="parent" select=".."/>
								<xsl:with-param name="next" select="." />
							</xsl:call-template>
						</Employee>
					</xsl:otherwise>
				</xsl:choose>
	    	</xsl:otherwise>
		</xsl:choose>
    </xsl:template>
    
    <xsl:template name="follow">
    	<xsl:param name="start"/>
    	<salary>
    		<xsl:attribute name="amount">
                <xsl:value-of select="$start/@amount"/>   
            </xsl:attribute>

            <xsl:attribute name="mount">
                <xsl:value-of select="$start/@mount"/>   
            </xsl:attribute>
    	</salary>
			
		<xsl:if test= "$start/following-sibling::*[@name=$start/@name and @surname=$start/@surname]">
			<xsl:call-template name="follow">
				<xsl:with-param name="start" select="$start/following-sibling::*[@name=$start/@name and @surname=$start/@surname]" />
    		</xsl:call-template>
    	</xsl:if>
    </xsl:template>
    
    <xsl:template name="follownext">
    	<xsl:param name="start"/>
    	<xsl:param name="parent" />
    	<xsl:param name="next" />

    	<salary>
    		<xsl:attribute name="amount">
				<xsl:value-of select="$next/@amount"/>
            </xsl:attribute>

            <xsl:attribute name="mount">
				<xsl:value-of select="name($parent)"/>   
            </xsl:attribute>
    	</salary>
    	
    	 <xsl:if test = "$next/following-sibling::*[@name=$start/@name and @surname=$start/@surname]">
    		<xsl:call-template name="follownext">
    			<xsl:with-param name="start" select="$start"/>
    			<xsl:with-param name="parent" select="$parent" />
    			<xsl:with-param name="next" select="$next/following-sibling::*[@name=$start/@name and @surname=$start/@surname]" />
    		</xsl:call-template>
    	</xsl:if>
    </xsl:template>
    	
    <xsl:template name="followparent">
    	<xsl:param name="start"/>
    	<xsl:param name="parent" />
    	<xsl:param name="next" />
    	
		<xsl:call-template name="follownext">
    		<xsl:with-param name="start" select="$start" />
    		<xsl:with-param name="parent" select="$parent" />
    		<xsl:with-param name="next" select="$next" />
    	</xsl:call-template>
       	
		<xsl:if test="$parent/following-sibling::*[item/@name=$start/@name
					and item/@surname=$start/@surname]">
    		<xsl:call-template name="followparent">
    			<xsl:with-param name="start" select="$start"/>
    			<xsl:with-param name="parent" select="$parent/following-sibling::*[item/@name=$start/@name
					and item/@surname=$start/@surname]" />
    			<xsl:with-param name="next" select="$parent/following-sibling::*[item/@name=$start/@name
					and item/@surname=$start/@surname]/item[@name=$start/@name and @surname=$start/@surname]" />
    		</xsl:call-template>
    	</xsl:if>
     </xsl:template>
</xsl:stylesheet>