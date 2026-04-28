<?xml version="1.0"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">

    <xsl:output method="xml" indent="yes"/>

    <xsl:template match="Pay">
        <Employees>
            <xsl:apply-templates/>
        </Employees>
    </xsl:template>

    <xsl:template match="item">
		<xsl:variable name="name" select="@name" />
		<xsl:variable name="surname" select="@surname" />
		<xsl:choose>
			<xsl:when test="preceding-sibling::item[@name=$name and @surname=$surname]" />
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
			
		<xsl:if test= "$start/following-sibling::*[@name=$start/@name and @surname=$start/@surname]" >
			<xsl:call-template name="follow">
				<xsl:with-param name="start" select="$start/following-sibling::*[@name=$start/@name and @surname=$start/@surname]" />
    		</xsl:call-template>
    	</xsl:if>
    </xsl:template>
</xsl:stylesheet>